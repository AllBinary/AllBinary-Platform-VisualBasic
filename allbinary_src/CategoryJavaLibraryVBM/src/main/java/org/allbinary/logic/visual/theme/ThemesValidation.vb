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

    Public Class ThemesValidation
        Inherits Validation
        Implements DomNodeInterface
        Public f_themeVector As BasicArrayList
    

        Public Sub New()
        Me.f_themeVector = New BasicArrayListD()
        End Sub
    

        Public Sub New(ByVal node_ As Node)
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap)
        End Sub
    

        Public Overloads Overrides Function isValid() As Object
        Return True
        End Function
    

        Public Overloads Overrides Function validationInfo() As String
        Return Nothing
        End Function
    

        Public Overloads Overrides Function toValidationInfoDoc() As Document
        Return Nothing
        End Function
    

        Public Overloads Overrides Function toValidationInfoNode(ByVal document_ As Document) As Node
        Return Nothing
        End Function
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim node_ As Node = document_.createElement(ThemesData.getInstance().f_NAME)
        Dim size As Integer = Me.f_themeVector.size()
        If True Then
        Dim i As Integer = 0
        Do While i < size
            Dim themeDomNodeInterface As DomNodeInterface = CType(Me.f_themeVector.[get](i), DomNodeInterface)
            node_.appendChild(themeDomNodeInterface.toXmlNode(document_))
        jcontinue1:
            i += 1
        Loop
        End If
        jbreak1:
        Return node_
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

