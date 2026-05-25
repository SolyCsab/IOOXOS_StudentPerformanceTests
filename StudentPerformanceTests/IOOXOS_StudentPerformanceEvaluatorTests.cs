using Microsoft.VisualStudio.TestTools.UnitTesting;
using StudentPerformanceApp.Models;
using StudentPerformanceApp.Services;
using System;
using System.Collections.Generic;

namespace StudentPerformanceTests
{
    [TestClass]
    public class StudentPerformanceEvaluatorTests
    {
        private StudentPerformanceEvaluator evaluator = null!;

        private ScholarshipEvaluator scholarshipEvaluator = null!;

        [TestInitialize]
        public void Setup()
        {
            evaluator = new StudentPerformanceEvaluator();

            scholarshipEvaluator = new ScholarshipEvaluator();
        }

        [TestMethod]
        public void CalculateWeightedAverage_ValidRecords_ReturnsCorrectAverage()
        {
            var records = new List<CourseRecord>
            {
                new CourseRecord { Grade = 5, Credit = 3 },
                new CourseRecord { Grade = 3, Credit = 2 }
            };

            double result = evaluator.CalculateWeightedAverage(records);
            Assert.AreEqual(4, result);
        }

        // Null lista
        [TestMethod]
        public void CalculateWeightedAverage_NullList_ThrowsArgumentNullException()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() =>
                evaluator.CalculateWeightedAverage(null!));
        }

        // Üreslista
        [TestMethod]
        public void CalculateWeightedAverage_EmptyList_ThrowsArgumentException()
        {
            var records = new List<CourseRecord>();
            Assert.ThrowsExactly<ArgumentException>(() =>
                evaluator.CalculateWeightedAverage(records));
        }

        // 1-s alatti jegyek
        [TestMethod]
        public void CalculateWeightedAverage_GradeBelowOne_ThrowsArgumentException()
        {
            var records = new List<CourseRecord>
            {
                new CourseRecord { Grade = 0, Credit = 3 }
            };
            Assert.ThrowsExactly<ArgumentException>(() =>
                evaluator.CalculateWeightedAverage(records));
        }

        // 5-s feletti jegy
        [TestMethod]
        public void CalculateWeightedAverage_GradeAboveFive_ThrowsArgumentException()
        {
            var records = new List<CourseRecord>
            {
                new CourseRecord { Grade = 6, Credit = 3 }
            };

            Assert.ThrowsExactly<ArgumentException>(() =>
                evaluator.CalculateWeightedAverage(records));
        }

        // 0 esetén
        [TestMethod]
        public void CalculateWeightedAverage_CreditZero_ThrowsArgumentException()
        {
            var records = new List<CourseRecord>
            {
                new CourseRecord { Grade = 4, Credit = 0 }
            };
            Assert.ThrowsExactly<ArgumentException>(() =>
                evaluator.CalculateWeightedAverage(records));
        }

        // negatív szám esetén
        [TestMethod]
        public void CalculateWeightedAverage_NegativeCredit_ThrowsArgumentException()
        {
            var records = new List<CourseRecord>
            {
                new CourseRecord { Grade = 4, Credit = -1 }
            };
            Assert.ThrowsExactly<ArgumentException>(() =>
                evaluator.CalculateWeightedAverage(records));
        }

        // Példa átlagokkal
        [TestMethod]
        public void DetermineClassification_AverageTwo_ReturnsElegtelen()
        {
            string result = evaluator.DetermineClassification(2.0);
            Assert.AreEqual("Elégtelen", result);
        }

        [TestMethod]
        public void DetermineClassification_AverageThreePointFive_ReturnsKozepes()
        {
            string result = evaluator.DetermineClassification(3.5);
            Assert.AreEqual("Közepes", result);
        }

        [TestMethod]
        public void DetermineClassification_AverageFourPointFive_ReturnsJo()
        {
            string result = evaluator.DetermineClassification(4.5);
            Assert.AreEqual("Jó", result);
        }

        [TestMethod]
        public void DetermineClassification_AverageFourPointSix_ReturnsKivalo()
        {
            string result = evaluator.DetermineClassification(4.6);
            Assert.AreEqual("Kiváló", result);
        }

        // ösztöndíjjasok
        [TestMethod]
        public void IsEligible_AverageFourAndNoFailedSubjects_ReturnsTrue()
        {
            bool result = scholarshipEvaluator.IsEligible(4.0, 0);
            Assert.IsTrue(result);
        }

        // ösztöndíj nélküliek
        [TestMethod]
        public void IsEligible_AverageBelowFour_ReturnsFalse()
        {
            bool result = scholarshipEvaluator.IsEligible(3.9, 0);
            Assert.IsFalse(result);
        }

        // bukások tesztej
        [TestMethod]
        public void IsEligible_HasFailedSubject_ReturnsFalse()
        {
            bool result = scholarshipEvaluator.IsEligible(4.5, 1);
            Assert.IsFalse(result);
        }

        // Negatív bukás
        [TestMethod]
        public void IsEligible_NegativeFailedSubjects_ThrowsArgumentException()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                scholarshipEvaluator.IsEligible(4.5, -1));
        }

        [TestMethod]
        public void IsEligible_InvalidAverageBelowOne_ThrowsArgumentException()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                scholarshipEvaluator.IsEligible(0.9, 0));
        }

        // 5 feletti átlag
        [TestMethod]
        public void IsEligible_InvalidAverageAboveFive_ThrowsArgumentException()
        {
            // Hibavárás
            Assert.ThrowsExactly<ArgumentException>(() =>
                scholarshipEvaluator.IsEligible(5.1, 0));
        }
    }
}