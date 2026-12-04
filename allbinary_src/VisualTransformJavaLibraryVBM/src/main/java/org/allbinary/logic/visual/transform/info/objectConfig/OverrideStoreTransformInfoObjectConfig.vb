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

    Public Class OverrideStoreTransformInfoObjectConfig
        Inherits GenericStoreTransformInfoObjectConfig
    

        Public Sub New(ByVal abeClientInformation As AbeClientInformationInterface, ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(abeClientInformation, transformInfoInterface_)
        
        End Sub
    

        Public Sub New(ByVal abeClientInformation As AbeClientInformationInterface, ByVal transformInfoInterface_ As TransformInfoInterface, ByVal document_ As Document)
            MyBase.New(abeClientInformation, transformInfoInterface_, document_)
        
        Me.setDocument(Me.generate(Me.toXmlDoc()))
        End Sub
    

        Public Sub New(ByVal abeClientInformation As AbeClientInformationInterface, ByVal transformInfoInterface_ As TransformInfoInterface, ByVal name As String, ByVal type As String)
            MyBase.New(abeClientInformation, transformInfoInterface_, name, type)
        
        Me.setDocument(Me.generate(Me.toXmlDoc()))
        End Sub
    

        Public Overloads Overrides Function generate(ByVal objectConfigDocument As Document) As Document
        Dim newObjectConfigDocument As Document = MyBase.generate(objectConfigDocument)
        Return newObjectConfigDocument
        End Function
    End Class

End Namespace

