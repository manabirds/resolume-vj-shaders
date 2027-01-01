/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uWarpDepth", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.5 }, { "NAME": "uSheen", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ], "DESCRIPTION": "[Layer4 / Main Visual] Full-frame translucent silk ribbons fold through two-stage recursive domain warping, catching pearlescent specular sheen along raised height-gradient ridges like molten opal marble." }*/
float simpleNoise(vec2 p) {
    return sin(p.x * 2.0) * cos(p.y * 2.0) + 0.5 * sin(p.x * 4.0 + p.y * 4.0);
}
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    vec2 tCircle = vec2(cos(TIME * uSpeed * 0.5), sin(TIME * uSpeed * 0.5));
    
    vec2 q = vec2(simpleNoise(uv + tCircle), simpleNoise(uv + vec2(5.2, 1.3) - tCircle));
    vec2 r = vec2(simpleNoise(uv + uWarpDepth * q + tCircle * 0.5), simpleNoise(uv + uWarpDepth * q - tCircle * 0.5));
    float f = simpleNoise(uv + r);
    
    vec3 col = mix(vec3(0.05, 0.02, 0.15), vec3(0.1, 0.6, 0.8), f);
    col = mix(col, vec3(0.8, 0.3, 0.7), length(q));
    col += uSheen * pow(clamp(f, 0.0, 1.0), 3.0) * vec3(0.9, 0.95, 1.0);
    
    col *= (1.0 + 0.5 * pow(clamp(uAudioLow, 0.0, 1.0), 2.5));
    gl_FragColor = vec4(col, 1.0);
}
