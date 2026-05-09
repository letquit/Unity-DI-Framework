using System;
using UnityEngine;
using DependencyInjection; // 引用 DI 命名空间

namespace DependencyInjection
{
    /// <summary>
    /// 依赖注入消费者示例：
    /// 演示了如何同时使用字段注入和方法注入，以及如何依赖接口。
    /// </summary>
    public class ClassA : MonoBehaviour
    {
        // 私有字段，用于存储注入的 ServiceA
        // 注意：这里没有打 [Inject]，因为我们在下面用方法注入了
        private ServiceA serviceA;

        /// <summary>
        /// 字段注入示例：
        /// [Inject] 标记在私有字段上。
        /// Injector 会通过反射直接给这个字段赋值。
        /// 依赖的是接口 IEnvironmentSystem，实现了松耦合。
        /// </summary>
        [Inject]
        private IEnvironmentSystem environmentSystem;

        /// <summary>
        /// 方法注入示例：
        /// [Inject] 标记在方法上。
        /// Injector 会扫描该方法的参数（ServiceA），从容器中查找实例，
        /// 然后自动调用这个方法，并将实例作为参数传入。
        /// </summary>
        /// <param name="serviceA">由容器自动解析传入的 ServiceA 实例</param>
        [Inject]
        public void Init(ServiceA serviceA)
        {
            this.serviceA = serviceA;
            // 你可以在这里做一些初始化逻辑，而不仅仅是赋值
        }

        private void Start()
        {
            // 此时，所有的注入应该都已经完成了
            // 调用纯 C# 服务的方法
            serviceA.Initialize("ServiceA initialized from ClassA");
            
            // 调用接口服务的方法
            // ClassA 不需要知道 environmentSystem 具体是哪个类，只要能 Initialize 就行
            environmentSystem.Initialize();
        }
    }
}