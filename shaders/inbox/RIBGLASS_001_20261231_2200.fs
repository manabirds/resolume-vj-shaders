/*{
"ISFVSN": "2.0",
"TYPE": "SOURCE",
"DESCRIPTION": "[Layer4 / Main Visual] Iridescent liquid light gradients refract through vertical fluted ribbed glass pillars with soft chromatic dispersion.",
"INPUTS": [
{"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0},
{"NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0},
{"NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5},
{"NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0},
{"NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0}
]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * uSpeed;
    float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    float rib = sin(uv.x * uRibs * 6.2831853);
    float refUvX = uv.x + rib * uRefraction * (1.0 + audioMod);
    
    vec3 col = vec3(0.5) + vec3(0.5) * cos(6.2831853 * (refUvX * uIridescence + vec3(0.0, 0.33, 0.67) + t * 0.2));
    col *= (0.7 + 0.3 * abs(rib));
    
    gl_FragColor = vec4(col, 1.0);
}
