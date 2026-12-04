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

    Public Class Globals
        Public f_logUtil As LogUtil
        Public Shared f_instance As Globals

        Shared Sub New()
            Globals.f_instance = New Globals()
        End Sub

        Private Sub jfields_Globals()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As Globals
        Return Globals.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_Globals()
        End Sub
    

        Public Overridable Overloads Sub init(ByVal classLoader_ As ClassLoader, ByVal pathString As String)
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Dim appUrlGlobals_ As AppUrlGlobals = New AppUrlGlobals()
        appUrlGlobals_.setWebappPath(pathString)
        URLGLOBALS.init(appUrlGlobals_)
        WebappClassLoaderInfo.setLoader(classLoader_)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("Setting Up AllBinary System Configuration Args: ")
        stringBuffer.append(pathString)
        stringBuffer.append(" ClassLoader: ")
        stringBuffer.append(JR.getClass(classLoader_))
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, commonStrings_.f_INIT)
        Dim stringValidationUtil_ As StringValidationUtil = StringValidationUtil.getInstance()
        If stringValidationUtil_.isEmpty(pathString) Then
            stringBuffer.delete(0, stringBuffer.length())
            stringBuffer.append("No Path Provided. Using Process Path: ")
            stringBuffer.append(pathString)
            stringBuffer.append(CommonSeps.getInstance().f_SPACE)
            stringBuffer.append(CommonSeps.getInstance().f_EQUALS)
            stringBuffer.append(CommonSeps.getInstance().f_SPACE)
            stringBuffer.append(URLGLOBALS.getWebappPath())
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, commonStrings_.f_INIT)
        End If
        stringBuffer.delete(0, stringBuffer.length())
        stringBuffer.append("Webapp Path Set To: ")
        stringBuffer.append(URLGLOBALS.getWebappPath())
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, commonStrings_.f_INIT)
        End Sub
    End Class

End Namespace

