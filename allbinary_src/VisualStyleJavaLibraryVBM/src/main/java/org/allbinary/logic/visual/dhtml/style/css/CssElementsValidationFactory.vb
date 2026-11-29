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

    Public Class CssElementsValidationFactory
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal cssElementStyleNodeList As BasicArrayList) As BasicArrayList
        Dim styles As BasicArrayList = New BasicArrayListD()
        Dim size As Integer = cssElementStyleNodeList.size()
        Dim cssElementStyleNode As Node = Nothing
        Dim cssValidationInterface As ValidationInterface = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            cssElementStyleNode = CType(cssElementStyleNodeList.[get](index), Node)
            cssValidationInterface = CType(CssElementValidationFactory.getInstance(cssElementStyleNode), ValidationInterface)
            styles.add(cssValidationInterface)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return styles
        End Function
    

        Public Shared Overloads Function getInstance(ByVal hashMap As HashMap) As BasicArrayList
        Dim styles As BasicArrayList = New BasicArrayListD()
        Return styles
        End Function
    End Class

End Namespace

