/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Crisscrossing laser beams fire from symmetrical corner emitters, creating intense additive bright spots at their intersections.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uSweepAmp", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uBeamWidth", "TYPE": "float", "DEFAULT": 0.005, "MIN": 0.001, "MAX": 0.02 }, { "NAME": "uEmitterSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float layer3Alpha(vec3 col, float floorLow, float floorHigh) { float lum = dot(col, vec3(0.2126, 0.7152, 0.0722)); return smoothstep(floorLow, floorHigh, lum); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    uv.x = abs(uv.x);
    
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 6; i++) {
        float fi = float(i) - 3.0;
        float angle = uEmitterSpread * fi * 0.2 + sin(t + fi) * uSweepAmp;
        vec2 dir = vec2(cos(angle), sin(angle));
        
        vec2 origin = vec2(-0.8, fi * 0.1);
        vec2 pa = uv - origin;
        float h = clamp(dot(pa, dir), 0.0, 2.0);
        float d = length(pa - dir * h);
        
        col += vec3(0.0, 0.8, 1.0) * (uBeamWidth / (d + uBeamWidth)) * uGlow;
    }
    
    col += vec3(1.0, 1.0, 1.0) * shapeAudio(uAudioLow) * (1.0 / (length(uv) + 0.2));
    
    col = (1.0 - exp(-col * 1.3));
    col = acesApprox(col);
    float luma = max(col.r, max(col.g, col.b));
    float alpha = uAlphaMode > 0.5 ? layer3Alpha(col, 0.02, 0.08) : 1.0;
    alpha *= clamp(luma * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
