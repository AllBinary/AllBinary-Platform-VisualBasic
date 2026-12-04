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

    Public Class ContextConfigurationInterfaceFactory
        Public Shared f_instance As ContextConfigurationInterfaceFactory

        Shared Sub New()
            ContextConfigurationInterfaceFactory.f_instance = New ContextConfigurationInterfaceFactory()
        End Sub
    

        Public Shared Overloads Function getInstance() As ContextConfigurationInterfaceFactory
        Return ContextConfigurationInterfaceFactory.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal document_ As Document) As ContextConfigurationInterface
        Dim contextConfigurationData_ As ContextConfigurationData = ContextConfigurationData.getInstance()
        Dim contextConfigurationNode As Node = DomSearchHelper.getNode(contextConfigurationData_.f_NAME, document_.getChildNodes())
        Return CType(New ContextConfigurationView(contextConfigurationNode).getContextConfigurationInterface(), ContextConfigurationInterface)
        End Function
    

        Public Overridable Overloads Function getInstance(ByVal contextName As String) As ContextConfigurationInterface
        Dim abPath_ As AbPath = ContextConfigurationPathUtil.getAbPath(contextName)
        Dim contextConfigurationData_ As ContextConfigurationData = ContextConfigurationData.getInstance()
        Dim documentString As String = New CryptFileReader(contextConfigurationData_.f_UNCRYPTED_EXTENSION, contextConfigurationData_.f_ENCRYPTED_EXTENSION).[get](abPath_)
        Dim document_ As Document = DomDocumentHelper.create(documentString)
        Return Me.getInstance(document_)
        End Function
    End Class

End Namespace

