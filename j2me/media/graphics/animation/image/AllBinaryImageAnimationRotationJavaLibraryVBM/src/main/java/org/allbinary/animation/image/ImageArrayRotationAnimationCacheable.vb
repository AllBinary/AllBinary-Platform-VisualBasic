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

    Public Class ImageArrayRotationAnimationCacheable
        Inherits AdjustedImageArrayRotationAnimation
        Implements CacheableInterface
    

        Public Sub New(ByVal anyType As Object, ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New((CType(anyType, ImageArrayRotationAnimationInfo)).getImageArray(), (CType(anyType, ImageArrayRotationAnimationInfo)).getAngleInfoP(), (CType(anyType, ImageArrayRotationAnimationInfo)).getTotalAngle(), (CType(anyType, ImageArrayRotationAnimationInfo)).getDx(), (CType(anyType, ImageArrayRotationAnimationInfo)).getDy(), animationBehavior_)
        
        End Sub
    

        Public Overridable Overloads Function getKey() As Object
        Return NullUtil.getInstance().f_NULL_OBJECT
        End Function
    

        Public Overrides Function ToString() As String
        Return StringUtil.getInstance().f_EMPTY_STRING
        End Function

        Private Function jimpl_CacheableInterface_getKey_1() As Object Implements CacheableInterface.getKey
            Return Me.getKey()
        End Function
    End Class

End Namespace

