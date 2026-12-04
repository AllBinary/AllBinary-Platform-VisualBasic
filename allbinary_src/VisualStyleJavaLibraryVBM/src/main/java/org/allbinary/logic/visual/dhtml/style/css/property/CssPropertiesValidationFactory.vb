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

    Public Class CssPropertiesValidationFactory
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal nodeList As NodeList) As BasicArrayList
        Dim propertiesVector As BasicArrayList = New BasicArrayListD()
        If True Then
        Dim index As Integer = 0
        Do While index < nodeList.getLength()
            Dim node_ As Node = nodeList.item(index)
            If node_.getNodeName().compareTo(CssPropertyData.getInstance().f_NAME) = 0 Then
                Dim cssPropertyValidationInterface As ValidationInterface = CType(CssPropertyValidationFactory.getInstance(node_), ValidationInterface)
                propertiesVector.add(cssPropertyValidationInterface)
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return propertiesVector
        End Function
    

        Public Shared Overloads Function getInstance(ByVal hashMap As HashMap) As BasicArrayList
        Dim styles As BasicArrayList = New BasicArrayListD()
        Return styles
        End Function
    End Class

End Namespace

