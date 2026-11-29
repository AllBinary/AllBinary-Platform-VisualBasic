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

    Public Class BasicPaymentTypeUtil
        Public f_paymentTypeVector As BasicArrayList
        Public Shared f_instance As BasicPaymentTypeUtil

        Shared Sub New()
            BasicPaymentTypeUtil.f_instance = New BasicPaymentTypeUtil()
        End Sub

        Private Sub jfields_BasicPaymentTypeUtil()
            Me.f_paymentTypeVector = New BasicArrayListD()
        End Sub
    
    

        Public Shared Overloads Function getInstance() As BasicPaymentTypeUtil
        Return BasicPaymentTypeUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_BasicPaymentTypeUtil()
        End Sub
    

        Public Overridable Overloads Sub add(ByVal paymentType As BasicPaymentType)
        Me.f_paymentTypeVector.add(paymentType)
        End Sub
    

        Public Overridable Overloads Function [get](ByVal paymentTypeString As String) As BasicPaymentType
        Dim size As Integer = Me.f_paymentTypeVector.size()
        If True Then
        Dim i As Integer = 0
        Do While i < size
            Dim paymentType As BasicPaymentType = CType(Me.f_paymentTypeVector.[get](i), BasicPaymentType)
            If JString.compareTo(paymentType.getName(), paymentTypeString) = 0 Then
                Return paymentType
            End If
        jcontinue1:
            i += 1
        Loop
        End If
        jbreak1:
        Throw JR.toThrow(New JException("Unknown PaymentType: " & JR.str(paymentTypeString)))
        End Function
    

        Public Overridable Overloads Function isContain(ByVal paymentType As BasicPaymentType) As Boolean
        Return Me.f_paymentTypeVector.contains(paymentType)
        End Function
    

        Public Overridable Overloads Function difference(ByVal a_PaymentTypeVector As BasicArrayList) As BasicArrayList
        Dim diff As BasicArrayList = New BasicArrayListD()
        Dim size As Integer = Me.f_paymentTypeVector.size()
        If True Then
        Dim i As Integer = 0
        Do While i < size
            Dim paymentType As BasicPaymentType = CType(Me.f_paymentTypeVector.[get](i), BasicPaymentType)
            If Not (a_PaymentTypeVector.contains(paymentType)) Then
            diff.add(paymentType)
            End If
        jcontinue2:
            i += 1
        Loop
        End If
        jbreak2:
        Return diff
        End Function
    End Class

End Namespace

