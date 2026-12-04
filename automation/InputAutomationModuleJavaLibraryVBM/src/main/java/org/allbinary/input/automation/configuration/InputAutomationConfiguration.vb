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

    Public Class InputAutomationConfiguration
        Public f_logUtil As LogUtil
        Public f_installed As Boolean
        Public f_inputAutomationModuleConfigurationList As List
        Public Const f_FILENAME As String = "InputAutomationConfig.xml"

        Private Sub jfields_InputAutomationConfiguration()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_InputAutomationConfiguration()
        End Sub
    

        Public Shared Overloads Function getFile() As File
        Return New File(InputAutomationConfiguration.f_FILENAME)
        End Function
    

        Public Overridable Overloads Function isInstalled() As Boolean
        Return Me.f_installed
        End Function
    

        Public Overridable Overloads Sub setInstalled(ByVal installed As Boolean)
        Me.f_installed = installed
        Me.f_logUtil.putF("Installed: " & JR.str(installed), Me, "setIntalled")
        End Sub
    

        Public Overridable Overloads Function getInputAutomationModuleConfigurationList() As List
        Return Me.f_inputAutomationModuleConfigurationList
        End Function
    

        Public Overridable Overloads Sub save()
        Dim document_ As Document = DomDocumentHelper.create()
        Dim file_ As File = New File(InputAutomationConfiguration.f_FILENAME)
        FileUtil.getInstance().copy(New AbPath(file_.getAbsolutePath(), StringUtil.getInstance().f_EMPTY_STRING), New AbPath(JR.str(file_.getAbsolutePath()) & ".bak.xml", StringUtil.getInstance().f_EMPTY_STRING))
        Dim jaxbContext As JAXBContext = JAXBContext.newInstance("InputAutomationConfiguration")
        Dim marshaller As Marshaller = jaxbContext.createMarshaller()
        marshaller.setProperty(Marshaller.f_JAXB_FORMATTED_OUTPUT, True)
        marshaller.marshal(Me, document_)
        DomDocumentFileHelper.save(FileWrapperUtil.wrapFile(file_), document_)
        End Sub
    End Class

End Namespace

