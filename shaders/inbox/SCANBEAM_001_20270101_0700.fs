/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] High-intensity laser scan beams sweep across the outer perimeter, leaving stretched volumetric light streaks and fading phosphor afterglows.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    float a = atan(uv.y, uv.x);
    float r = length(uv);
    float bass = shapeAudio(uAudioLow);
    
    vec3 col = vec3(0.0);
    for (int i = 0; i < 8; i++) {
        float fi = float(i);
        if (fi >= uBeamCount) continue;
        float beamAng = t + fi * (6.2831853 / uBeamCount);
        float diff = abs(mod(a - beamAng + 3.14159265, 6.2831853) - 3.14159265);
        float beam = pow(max(0.0, 1.0 - diff * uSpread), uSharpness);
        
        vec3 bCol = mix(vec3(0.0, 1.0, 0.8), vec3(1.0, 0.1, 0.5), fi / uBeamCount);
        col += bCol * beam * (1.0 + bass * 2.0);
    }
    
    col = acesApprox(col);
    col *= smoothstep(0.1, 0.4, r);
    
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? smoothstep(0.02, 0.08, lum) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
