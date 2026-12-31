/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Linked great circles of a 4D stereographic projection weave together into a luminous floating toroidal halo around a clear center.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.6 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.88, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float r = length(uv);
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    vec3 col = vec3(0.0);
    float audioBoost = shapeAudio(audioBass) * uAudioGain;
    
    for (int i = 0; i < 14; i++) {
        float phaseOffset = float(i) * 0.447;
        float ringRadius = 0.55 + 0.15 * sin(t + phaseOffset) + audioBoost * 0.1;
        float ringDist = abs(r - ringRadius);
        float ringIntensity = smoothstep(0.03, 0.0, ringDist);
        
        vec3 ringColor = 0.5 + 0.5 * cos(6.2831853 * (float(i) / 14.0 + vec3(0.0, 0.33, 0.67) + tCircle.x * 0.2));
        col += ringColor * ringIntensity * uGlow;
    }
    
    col = acesApprox(col);
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    alpha *= smoothstep(uCenterGap, uCenterGap + 0.08, r);
    
    gl_FragColor = vec4(col, alpha);
}
