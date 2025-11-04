Task requirements and conditions


1. Use tests developed from task #3 (Web UI automation) as a source. You can modify or update your tests based on your needs.

2. Create 2 different projects (NUnit and xUnit based).

3. Implement several features for BOTH runner types:

a. Test parallelization.

b. Test setup/tear down.

c. Data provider.

d. Category.

4. As a result, provide artifacts to compare the work of 2 runners.

5. Make your own decision witch runner type is more convenient to you.



I chose NUnit because it is simpler and more intuitive for UI automation with Selenium. NUnit provides clear lifecycle attributes like [SetUp] and [TearDown], which makes browser initialization and cleanup straightforward. Test data feeding and categorization are also easier to implement using [TestCaseSource] and [Category] attributes.

NUnit is widely used in Selenium learning materials and industry examples. Overall, for this specific task and level of complexity, NUnit offers better readability and a smoother learning experience.