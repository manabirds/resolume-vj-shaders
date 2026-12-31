/*{
"ISFVSN": "2.0",
"TYPE": "SOURCE",
"DESCRIPTION": "[Layer4 / Main Visual] Undulating northern lights curtains ripple vertically across the full viewport through anisotropic noise fields.",
"INPUTS": [
{"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.5},
{"NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0},
{"NAME": "uHeight", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.7},
{"NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5},
{"NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0}
]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * uSpeed;
    float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec2 p = vec2(uv.x * uScale, uv.y * 0.2 + sin(uv.x * 2.0 + t) * 0.2);
    float n = sin(p.x + t) * cos(p.y - t) + sin(p.x * 2.1 - t * 1.5) * 0.5;
    
    float curtain = smoothstep(-0.5, uHeight, uv.y + n * 0.3);
    curtain *= smoothstep(0.8, -0.2, uv.y + n * 0.3);
    
    vec3 col = vec3(0.0, 0.8, 0.4) * curtain * uIntensity;
    col += vec3(0.1, 0.4, 0.9) * curtain * audioMod * 1.5;
    col += vec3(0.7, 0.1, 0.8) * pow(curtain, 2.0) * 0.5;
    
    gl_FragColor = vec4(col, 1.0);
}
