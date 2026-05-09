using System;
using UnityEngine;
using DependencyInjection; // 引用 DI 命名空间

namespace DependencyInjection
{
    /// <summary>
    /// 依赖注入消费者示例 B：
    /// 演示了字段注入、方法注入和工厂模式的混合使用。
    /// </summary>
    public class ClassB : MonoBehaviour
    {
        /// <summary>
        /// 字段注入：直接注入 ServiceA 实例
        /// 这个 ServiceA 是由 Provider.ProvideServiceA() 创建的
        /// </summary>
        [Inject]
        ServiceA serviceA;

        /// <summary>
        /// 字段注入：直接注入 ServiceB 实例
        /// 这个 ServiceB 是由 Provider.ProvideServiceB() 创建的
        /// </summary>
        [Inject]
        ServiceB serviceB;

        /// <summary>
        /// 通过方法注入的工厂
        /// 这个 FactoryA 是由 Provider.ProvideFactoryA() 创建的
        /// </summary>
        FactoryA factoryA;

        /// <summary>
        /// 方法注入：注入 FactoryA 工厂
        /// Injector 会自动解析 FactoryA 参数并调用此方法
        /// </summary>
        /// <param name="factoryA">由容器自动解析传入的 FactoryA 实例</param>
        [Inject]
        public void Init(FactoryA factoryA)
        {
            this.factoryA = factoryA;
        }

        private void Start()
        {
            // 使用直接注入的 ServiceA
            // 这个实例是在 Provider 中通过 new ServiceA() 创建的
            serviceA.Initialize("ServiceA initialized from ClassB");
            
            // 使用直接注入的 ServiceB
            serviceB.Initialize("ServiceB initialized from ClassB");
            
            // 使用工厂创建新的 ServiceA 实例
            // 注意：FactoryA 内部有缓存逻辑，所以这里可能返回的是单例实例
            factoryA.CreateServiceA().Initialize("ServiceA initialized from FactoryA");
        }
    }
}