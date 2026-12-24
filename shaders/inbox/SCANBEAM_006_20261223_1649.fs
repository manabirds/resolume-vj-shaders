/*{ "ISFVSN": "2.0", "TYPE": "ISFSOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sweeping laser scan beams and volumetric light streaks for LED overlay.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
#define PI 3.14159265359

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    
    float audioL = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    for (int i = 0; i < 16; i++) {
        if (float(i) >= uBeamCount) break;
        float fi = float(i);
        
        float angle = (fi / uBeamCount) * PI + t * (0.5 + fi * 0.1);
        vec2 dir = vec2(cos(angle), sin(angle));
        
        float d = abs(dot(uv, vec2(-dir.y, dir.x)));
        float beam = pow(uSpread / (d * uSharpness + 0.01), 1.5);
        
        vec3 beamCol = mix(vec3(0.0, 1.0, 0.9), vec3(0.9, 0.1, 1.0), fi / uBeamCount);
        col += beamCol * beam * (1.0 + audioL * 1.5);
    }
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
