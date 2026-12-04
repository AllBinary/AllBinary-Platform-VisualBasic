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

    Public Class AdminConfiguration
        Implements AdminConfigurationInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_contextConfigurationInterface As ContextConfigurationInterface

        Private Sub jfields_AdminConfiguration()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_AdminConfiguration()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Me.f_contextConfigurationInterface = ContextConfigurationInterfaceFactory.getInstance().getInstance(AdminConfigurationData.f_CONTEXTNAME)
        End Sub
    

        Public Sub New(ByVal request As HttpServletRequest)
            Me.jfields_AdminConfiguration()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Me.getFormData(New RequestParams(request).toHashMap())
        End Sub
    

        Public Sub New(ByVal storeHashMap As HashMap)
            Me.jfields_AdminConfiguration()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Me.getFormData(storeHashMap)
        End Sub
    

        Public Overloads Sub getFormData(ByVal storeHashMap As HashMap)
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "getFormData")
        Me.setContextConfigurationInterface(CType(New ContextConfiguration(storeHashMap), ContextConfigurationInterface))
        End Sub
    

        Public Overridable Overloads Sub write()
        Dim contextConfigurationDomDocumentMapping_ As ContextConfigurationDomDocumentMapping = New ContextConfigurationDomDocumentMapping(Me.getContextConfigurationInterface())
        Dim cryptFileWriter_ As CryptFileWriter = New CryptFileWriter(ContextConfigurationData.getInstance().f_UNCRYPTED_EXTENSION, ContextConfigurationData.getInstance().f_ENCRYPTED_EXTENSION)
        cryptFileWriter_.write(ContextConfigurationPathUtil.getAbPath(AdminConfigurationData.f_CONTEXTNAME), contextConfigurationDomDocumentMapping_.toXmlDoc())
        End Sub
    

        Public Overridable Overloads Function getContextConfigurationInterface() As ContextConfigurationInterface
        Return Me.f_contextConfigurationInterface
        End Function
    

        Public Overridable Overloads Sub setContextConfigurationInterface(ByVal contextConfigurationInterface_ As ContextConfigurationInterface)
        Me.f_contextConfigurationInterface = contextConfigurationInterface_
        End Sub

        Private Sub jimpl_AdminConfigurationInterface_write_1() Implements AdminConfigurationInterface.write
            Me.write()
        End Sub

        Private Function jimpl_AdminConfigurationInterface_getContextConfigurationInterface_2() As ContextConfigurationInterface Implements AdminConfigurationInterface.getContextConfigurationInterface
            Return Me.getContextConfigurationInterface()
        End Function

        Private Sub jimpl_AdminConfigurationInterface_setContextConfigurationInterface_3(ByVal jp0 As ContextConfigurationInterface) Implements AdminConfigurationInterface.setContextConfigurationInterface
            Me.setContextConfigurationInterface(jp0)
        End Sub
    End Class

End Namespace

