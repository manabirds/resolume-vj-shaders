/*{
"ISFVSN": "2.0",
"TYPE": "SOURCE",
"DESCRIPTION": "[Layer4 / Main Visual] A hyperbolic Poincare disk {3,8} tiling generates infinite recursive polygons framed by a golden rim.",
"INPUTS": [
{"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 2.0},
{"NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.6},
{"NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5},
{"NAME": "uHueStep", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.5},
{"NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0}
]
}*/
vec3 acesApprox(vec3 x) {
    return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float r = length(uv);
    float t = TIME * uSpeed;
    
    vec2 p = uv;
    float accum = 0.0;
    for(int i=0; i<6; i++) {
        float d = dot(p, p);
        if(d > 0.0) p = p / d * 1.2 - vec2(sin(t*0.2), cos(t*0.3)) * 0.2;
        accum += sin(p.x * uHueStep + t);
    }
    
    vec3 col = vec3(0.1, 0.4, 0.8) * sin(accum + vec3(0.0, 2.0, 4.0)) * 0.5 + 0.5;
    col *= uGlow;
    
    float rim = smoothstep(0.95, 0.98, r) * (1.0 - smoothstep(0.98, 1.0, r));
    col += vec3(1.0, 0.85, 0.4) * rim * 3.0;
    
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
