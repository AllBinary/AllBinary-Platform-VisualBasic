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

    Public Class InputAutomationRobotOSGIServiceVisitor
        Implements OSGIServiceVisitorInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings

        Private Sub jfields_InputAutomationRobotOSGIServiceVisitor()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_InputAutomationRobotOSGIServiceVisitor()
        End Sub
    

        Public Overridable Overloads Function visit(ByVal anyType As Object) As Object
        Return Me.visit(CType(anyType, OSGIServiceInterface))
        End Function
    

        Public Overridable Overloads Function visit(ByVal osgiServiceInterface_ As OSGIServiceInterface) As Object
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "visit")
            Dim inputAutomationRobotServiceInterface_ As InputAutomationRobotServiceInterface = CType(osgiServiceInterface_, InputAutomationRobotServiceInterface)
            Dim inputRobotInterfaceArray As InputRobotInterface() = inputAutomationRobotServiceInterface_.getInputRobotInterfaceArray()
            If True Then
            Dim index As Integer = 0
            Do While index < inputRobotInterfaceArray.Length
                Me.f_logUtil.putF("Adding: " & JR.str(inputRobotInterfaceArray(index).getName()), Me, "visit")
                InputRobotFactory.getInstance().add(inputRobotInterfaceArray(index))
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            Return True
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "visit", e)
            Return False
            Else
                Throw
            End If
        End Try
        End Function

        Private Function jimpl_OSGIServiceVisitorInterface_visit_1(ByVal jp0 As OSGIServiceInterface) As Object Implements OSGIServiceVisitorInterface.visit
            Return Me.visit(jp0)
        End Function

        Private Function jimpl_VisitorInterface_visit_1(ByVal jp0 As Object) As Object Implements VisitorInterface.visit
            Return Me.visit(jp0)
        End Function
    End Class

End Namespace

