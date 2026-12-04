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

    Public Class InputFeatureFactory
        Public f_REMOVE_DUPLICATE_KEY_PRESSES As InputFeature
        Public f_INPUT_MAPPING As InputFeature
        Public f_MULTI_KEY_PRESS As InputFeature
        Public f_SINGLE_KEY_REPEAT_PRESS As InputFeature
        Public f_SINGLE_KEY_PRESS As InputFeature
        Public Shared f_instance As InputFeatureFactory

        Shared Sub New()
            InputFeatureFactory.f_instance = New InputFeatureFactory()
        End Sub

        Private Sub jfields_InputFeatureFactory()
            Me.f_REMOVE_DUPLICATE_KEY_PRESSES = New InputFeature("Remove Duplicate Key Presses")
            Me.f_INPUT_MAPPING = New InputFeature("Input Mapping")
            Me.f_MULTI_KEY_PRESS = New InputFeature("Multi Key Press")
            Me.f_SINGLE_KEY_REPEAT_PRESS = New InputFeature("Single Key Repeat Press")
            Me.f_SINGLE_KEY_PRESS = New InputFeature("Single Key Press")
        End Sub
    

        Public Shared Overloads Function getInstance() As InputFeatureFactory
        Return InputFeatureFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_InputFeatureFactory()
        End Sub
    

        Public Overridable Overloads Function isSingleKeyProcessing() As Boolean
        Dim features_ As Features = Features.getInstance()
        If features_.isFeature(Me.f_SINGLE_KEY_REPEAT_PRESS) OrElse features_.isFeature(Me.f_SINGLE_KEY_PRESS) Then
            Return True
        Else
            Return False
        End If
        End Function
    End Class

End Namespace

