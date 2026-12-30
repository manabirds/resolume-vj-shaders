/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "A razor-thin curtain of coherent scanning laser light sweeps continuously across the field, throwing extended volumetric light tails behind its rotating edge.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398165;
    float audioBoost = shapeAudio(uAudioLow);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    vec3 col = vec3(0.0);
    for (float i = 0.0; i < 16.0; i++) {
        if (i >= uBeamCount) break;
        float beamAngle = t + i * (6.2831853 / uBeamCount);
        float diff = abs(mod(theta - beamAngle + 3.14159265, 6.2831853) - 3.14159265);
        float intensity = pow(max(0.0, 1.0 - diff * (1.0 + uSpread)), uSharpness);
        intensity *= (1.0 + audioBoost * 2.0) / max(r + 0.1, 0.2);
        
        vec3 beamCol = vec3(0.1, 0.85, 1.0) * intensity;
        if (mod(i, 2.0) == 1.0) beamCol = vec3(0.9, 0.2, 1.0) * intensity;
        col += beamCol;
    }
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(smoothstep(0.02, 0.08, luma) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
