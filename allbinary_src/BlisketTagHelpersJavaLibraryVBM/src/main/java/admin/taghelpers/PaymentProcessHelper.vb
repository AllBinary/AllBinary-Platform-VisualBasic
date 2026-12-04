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

    Public Class PaymentProcessHelper
        Inherits TagHelper
        Public f_paymentProcessorComponent As PaymentProcessorComponent
    

        Public Sub New(ByVal propertiesHashMap As HashMap, ByVal pageContext As PageContext)
        Dim transformInfoInterface_ As TransformInfoHttpInterface = CType(TransformInfoHttpFactory.getInstance(propertiesHashMap, pageContext), TransformInfoHttpInterface)
        Me.f_paymentProcessorComponent = New PaymentProcessorComponent(transformInfoInterface_)
        End Sub
    

        Public Overridable Overloads Function process() As String
        Return Me.f_paymentProcessorComponent.view()
        End Function
    End Class

End Namespace

