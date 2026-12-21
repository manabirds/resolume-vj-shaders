/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-sharp sweeping laser scan beams and stretched volumetric light streaks on pure pitch-black background.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    vec3 col = vec3(0.0);
    float audio = shapeAudio(uAudioLow);
    
    for (float i = 0.0; i < 16.0; i++) {
        if (i >= uBeamCount) break;
        float angle = i * 6.28318 / uBeamCount + t * (mod(i, 2.0) == 0.0 ? 1.0 : -1.0);
        vec2 dir = vec2(cos(angle), sin(angle));
        float d = abs(dot(uv, dir));
        float beam = pow(max(0.0, 1.0 - d / uSpread), uSharpness);
        
        vec3 beamColor = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.2, 0.8), i / uBeamCount);
        col += beamColor * beam * (1.0 + audio * 2.0);
    }
    
    col = smoothstep(0.02, 0.08, col);
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
