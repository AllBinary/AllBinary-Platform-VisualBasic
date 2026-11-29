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

    Public Class ImageArrayRotationAnimationCacheableInterfaceFactory
        Implements CacheableInterfaceFactoryInterface

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal key As Object) As CacheableInterface
        Return New ImageArrayRotationAnimationCacheable(key, AnimationBehavior.getInstance())
        End Function

        Private Function jimpl_CacheableInterfaceFactoryInterface_getInstance_1(ByVal jp0 As Object) As CacheableInterface Implements CacheableInterfaceFactoryInterface.getInstance
            Return Me.getInstance(jp0)
        End Function
    End Class

End Namespace

