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

    Public Class UserConfigurationInterfaceFactory
        Public Const f_configurationName As String = "DefaultUserConfiguration"
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal document_ As Document) As UserConfigurationInterface
        Dim configurationNode As Node = DomSearchHelper.getNode(UserConfigurationData.f_NAME, document_.getChildNodes())
        Return CType(New UserConfigurationView(configurationNode).getUserConfigurationInterface(), UserConfigurationInterface)
        End Function
    

        Public Shared Overloads Function getInstance(ByVal userRole_ As UserRole) As UserConfigurationInterface
        Dim abPath_ As AbPath = New AbPath(JR.str(URLGLOBALS.getMainPath()) & JR.str(FREEBLISKET_PATH_GLOBALS.getInstance().f_USERCONFIGURATIONPATH), JR.str(UserConfigurationInterfaceFactory.f_configurationName) & JR.str(JR.toString(userRole_)) & JR.str(AbPathData.getInstance().f_EXTENSION_SEP) & JR.str(UserConfigurationData.f_UNCRYPTED_EXTENSION))
        Dim documentString As String = New CryptFileReader(UserConfigurationData.f_UNCRYPTED_EXTENSION, UserConfigurationData.f_ENCRYPTED_EXTENSION).[get](abPath_)
        Dim document_ As Document = DomDocumentHelper.create(documentString)
        Return UserConfigurationInterfaceFactory.getInstance(document_)
        End Function
    

        Public Shared Overloads Function getInstance() As UserConfigurationInterface
        Return New UserConfiguration()
        End Function
    End Class

End Namespace

