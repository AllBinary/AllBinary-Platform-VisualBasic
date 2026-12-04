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

    Public Class BasicProbabilityAIDataFactory

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getInstance() As ABHashtable
        Dim likelyhoodIntegerArray As Object()() = JR.newArray2(Of Object)(Canvas.f_KEY_NUM9 + 1, 2)
        Dim smallIntegerSingletonFactory_ As SmallIntegerSingletonFactory = SmallIntegerSingletonFactory.getInstance()
        likelyhoodIntegerArray(Canvas.f_UP)(0) = smallIntegerSingletonFactory_.getAt(0)
        likelyhoodIntegerArray(Canvas.f_UP)(1) = smallIntegerSingletonFactory_.getAt(10)
        likelyhoodIntegerArray(Canvas.f_DOWN)(0) = smallIntegerSingletonFactory_.getAt(10)
        likelyhoodIntegerArray(Canvas.f_DOWN)(1) = smallIntegerSingletonFactory_.getAt(14)
        likelyhoodIntegerArray(Canvas.f_LEFT)(0) = smallIntegerSingletonFactory_.getAt(14)
        likelyhoodIntegerArray(Canvas.f_LEFT)(1) = smallIntegerSingletonFactory_.getAt(18)
        likelyhoodIntegerArray(Canvas.f_RIGHT)(0) = smallIntegerSingletonFactory_.getAt(18)
        likelyhoodIntegerArray(Canvas.f_RIGHT)(1) = smallIntegerSingletonFactory_.getAt(22)
        likelyhoodIntegerArray(Canvas.f_KEY_NUM7)(0) = smallIntegerSingletonFactory_.getAt(22)
        likelyhoodIntegerArray(Canvas.f_KEY_NUM7)(1) = smallIntegerSingletonFactory_.getAt(26)
        likelyhoodIntegerArray(Canvas.f_KEY_NUM9)(0) = smallIntegerSingletonFactory_.getAt(26)
        likelyhoodIntegerArray(Canvas.f_KEY_NUM9)(1) = smallIntegerSingletonFactory_.getAt(30)
        likelyhoodIntegerArray(Canvas.f_KEY_NUM1)(0) = smallIntegerSingletonFactory_.getAt(30)
        likelyhoodIntegerArray(Canvas.f_KEY_NUM1)(1) = smallIntegerSingletonFactory_.getAt(40)
        Dim repeatLikelyhoodIntegerArray As Object() = New Object((Canvas.f_KEY_NUM9 + 1) - 1) {}
        repeatLikelyhoodIntegerArray(Canvas.f_UP) = smallIntegerSingletonFactory_.getAt(0)
        repeatLikelyhoodIntegerArray(Canvas.f_DOWN) = smallIntegerSingletonFactory_.getAt(0)
        repeatLikelyhoodIntegerArray(Canvas.f_LEFT) = smallIntegerSingletonFactory_.getAt(0)
        repeatLikelyhoodIntegerArray(Canvas.f_RIGHT) = smallIntegerSingletonFactory_.getAt(0)
        repeatLikelyhoodIntegerArray(Canvas.f_KEY_NUM7) = smallIntegerSingletonFactory_.getAt(0)
        repeatLikelyhoodIntegerArray(Canvas.f_KEY_NUM9) = smallIntegerSingletonFactory_.getAt(0)
        repeatLikelyhoodIntegerArray(Canvas.f_KEY_NUM1) = smallIntegerSingletonFactory_.getAt(10)
        Dim inputProbability_ As InputProbability = New InputProbability(likelyhoodIntegerArray, repeatLikelyhoodIntegerArray, 42, NoTimeDelayHelper.f_SINGLETON)
        Return inputProbability_.toHashtable()
        End Function
    End Class

End Namespace

