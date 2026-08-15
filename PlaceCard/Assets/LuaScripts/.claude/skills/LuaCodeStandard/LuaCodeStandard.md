---
name: LuaCodeStandard
description: lua代码编写应该遵守的规范。当用户的需求涉及到lua文件，且有创建、完成、完善、修改时或者提到规范时被使用。

---

# 创建、修改Lua代码时应遵守的规范

## 命名规范
    1.类命名：帕斯卡命名，单词首字母大写，如：PlayerModel
    2.函数命名：同类名
    3.公有变量命名：驼峰命名，第一个字母小写，其余首字母大写。如：firstName
    4.私有变量命名：以小m开头，后面单词首字母均大写。如：mAttackPower
    5.局部函数命名：同私有变量
    6.参数名命名：同公有变量
    7、任何情况下不应该由外部访问的成员，使用双下划线打头，如：构造函数__init
    8.所有UI脚本以UI打头，即UIxxxx
    9.系统功能扩展函数：全部使用小写，不用下划线，如：要对table的扩展：table.sort
    10.所有协程函数体以"Co"打头，如：CoAsyncLoad，表示该函数必须运行在协程中，并且可以使用任意协程相关函数
    11.所有Unity Object均使用全局函数IsNull判空(很重要)
    
## 类定义和使用
    1.所有公有函数，需要用到当前实例的采用“当前类名:函数名”的形式,如：function UISevenDayView:GetReward(...)。
    不需要用到当前实例则"当前类名.函数名"。
    2.所有函数重载不使用参数中传入变长参数的形式,即：
    UISevenDayModel:GetReward(...) 这种是不正确的。
    而应该明确表示重载函数的目的，通过Byxxx来定义，如:
    GetRewardByProsperity,GetRewardByDay
    2.所有私有函数一定要先定义，后调用
    3.__init不需要调用base.__init，底层会自动调用基类构造函数，__delete也一样
    4.所有定义回调的地方，都需要预先声明回调和注释说明回调原型，让使用者一目了然

## 单例类定义和使用
    1、单例类从Singleton继承，不要重写GetInstance、Delete方法
	2、单例类定义时内部函数书写规范同上：类定义和使用
	3、单例类调用一律使用singletonClass:GetInstance():function/.var访问
	4、除了局部变量，不要使用成员变量或者全局变量缓存单例类引用，如：inst = singletonClass:GetInstance(),inst:function/.var，因为单例类销毁后inst还会存在引用
	5、单例类的Instace只用来查询该单例类是否已经被创建，如：if singletonClass.Instance ~= nil then singletonClass:Delete() end

## 数据类定义和使用
	1、数据类：对普通类增加访问限制，具体为：不能对不存在的域进行读写。目的：减少因为笔误而造成的不可察Bug
	2、定义格式使用：DataClass("dataClassName", dataTable)
	3、dataTable是一张普通表，定义了该数据成员的域，必须初始化，不能有nil值
	4、定义以后不能新增数据域，访问不存在的域会提示错误，New新的数据实例同New新的类实例

## 常量类定义和使用
	1、常量类：对普通类增加访问限制，具体为：不能对不存在的域进行读写，数据域只读，不可写。目的：减少因为笔误而造成的不可察Bug
	2、定义格式使用：ConstClass("constClassName", constTable)，一般用于配置表等数据，一旦生成只能查表，不能写表
	3、定义以后查询不存在的域、写不存在的域、写存在的域都会有错误提示

## UI窗口代码规范
	1、严格遵守MVC架构：Model层数据、View层窗口组件操作、Ctrl层数据操作
	2、View层直接依赖Ctrl层，间接依赖Model层（只读）；Ctrl层依赖Model层；Model层不依赖Ctrl和View层
	3、Ctrl层没有状态，可以操作游戏逻辑和Model层数据；View层除了读取配置表，不能直接操作任何游戏逻辑
	4、逻辑的运行不能依赖窗口的Ctrl层，如果需要这样的控制代码，写到游戏逻辑模块中
	5、窗口Model层不存游戏数据，它的生命周期是和窗口绑定在一起的，只能缓存用户操作，比如：当前选择了那个服务器做登陆服务器
	6、窗口Model层是针对窗口的数据，是游戏数据中心的一个抽取，比如数据中心UserData可能包括用户名、背包、Vip、英雄等等数据，但是用于界面可能只是从用户名、Vip提取部分数据展示

## 工具类代码规范
	1、所有和UI界面相关的公共函数添加到UIUtil
	2、所有和Lua语言直接相关的公共函数添加到LuaUtil
	3、所有对table操作的扩展函数添加到TableUtil

## 框架代码规范
	1、原则：保证框架代码的可迁移，如果需要迁移到新项目，可以不修改任何代码，或者修改很少的粘合代码即可使用
	2、如果需要完善框架，框架内的代码理论山不要牵涉任何游戏逻辑，一般只提供管理类和基类，和业务相关的子类不要放在框架中