' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
' 
' By agreeing to this license you and any business entity you represent are
' legally bound to the AllBinary Open License Version 1 legal agreement.
' 
' You may obtain the AllBinary Open License Version 1 legal agreement from
' AllBinary or the root directory of AllBinary's AllBinary Platform repository.
' 
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Class ImageArrayRotationAnimationPool
        Inherits BasicArrayListResetablePool
        Public Shared f_IMAGE_ROTATION_ANIMATION_POOL As PoolInterface

        Shared Sub New()
            ImageArrayRotationAnimationPool.f_IMAGE_ROTATION_ANIMATION_POOL = New ImageArrayRotationAnimationPool(New ImageArrayRotationAnimationCacheableInterfaceFactory())
        End Sub
    

        Public Sub New(ByVal cacheableInterfaceFactoryInterface As CacheableInterfaceFactoryInterface)
            MyBase.New(cacheableInterfaceFactoryInterface)
        
        End Sub
    

        Public Shared Overloads Function getInstance() As PoolInterface
        Return ImageArrayRotationAnimationPool.f_IMAGE_ROTATION_ANIMATION_POOL
        End Function
    

        Public Overloads Overrides Function remove(ByVal key As Object) As CacheableInterface
        Dim cacheableInterface As CacheableInterface = MyBase.remove(key)
        Dim allBinaryImageRotationAnimationInfo As ImageArrayRotationAnimationInfo = CType(key, ImageArrayRotationAnimationInfo)
        Dim imageArrayRotationAnimationCacheable As ImageArrayRotationAnimationCacheable = (CType(cacheableInterface, ImageArrayRotationAnimationCacheable))
        imageArrayRotationAnimationCacheable.setImageArray(allBinaryImageRotationAnimationInfo.getImageArray())
        Return cacheableInterface
        End Function
    End Class

End Namespace

