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

    Public Class GenericProfileDataWorkerType
        Implements GenericProfileDataWorkerTypeInterface
        Public f_name As String
        Public Shared f_hashMap As HashMap
        Public Shared f_SAVED_CAPTURE As GenericProfileDataWorkerType
        Public Shared f_SCREEN_CAPTURE As GenericProfileDataWorkerType
        Public Shared f_COMPARISON As GenericProfileDataWorkerType
        Public Shared f_MOTION As GenericProfileDataWorkerType

        Shared Sub New()
            GenericProfileDataWorkerType.f_hashMap = StdUtil.getInstance().createHashMap()
            GenericProfileDataWorkerType.f_SAVED_CAPTURE = SavedCaptureGenericProfileDataWorkerType.f_SAVED_CAPTURE
            GenericProfileDataWorkerType.f_SCREEN_CAPTURE = New GenericProfileDataWorkerType("Screen " & JR.str(InputImageType.f_CAPTURE.getName()))
            GenericProfileDataWorkerType.f_COMPARISON = New GenericProfileDataWorkerType(InputImageType.f_COMPARISON.getName())
            GenericProfileDataWorkerType.f_MOTION = New GenericProfileDataWorkerType(InputImageType.f_MOTION.getName())
        End Sub
    

        Public Sub New(ByVal name As String)
        Me.setName(name)
        GenericProfileDataWorkerType.f_hashMap.put(Me.getName(), Me)
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Sub setName(ByVal name As String)
        Me.f_name = name
        End Sub
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim node_ As Node = ModDomHelper.createTextNode(document_, GenericProfileDataWorkerData.f_NAME, Me.f_name)
        Return node_
        End Function
    

        Public Overrides Function ToString() As String
        Return "GenericProfileDataWorkerType: " & JR.str(Me.getName())
        End Function
    

        Public Shared Overloads Function getInstance(ByVal node_ As Node) As GenericProfileDataWorkerType
        Dim name As String = DomNodeHelper.getTextNodeValue(node_)
        Return CType(GenericProfileDataWorkerType.f_hashMap.[get](name), GenericProfileDataWorkerType)
        End Function

        Private Function jimpl_GenericProfileDataWorkerTypeInterface_getName_1() As String Implements GenericProfileDataWorkerTypeInterface.getName
            Return Me.getName()
        End Function

        Private Sub jimpl_GenericProfileDataWorkerTypeInterface_setName_2(ByVal jp0 As String) Implements GenericProfileDataWorkerTypeInterface.setName
            Me.setName(jp0)
        End Sub

        Private Function jimpl_GenericProfileDataWorkerTypeInterface_toXmlNode_3(ByVal jp0 As Document) As Node Implements GenericProfileDataWorkerTypeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

