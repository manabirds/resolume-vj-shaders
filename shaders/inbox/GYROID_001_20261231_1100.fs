/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A continuous forward camera glides through the hollow interior of an airy triply periodic gyroid lattice whose razor-thin translucent membranes glow along crisp grazing Fresnel edges against pure pitch blackness while rhythmic thickness swells open and pinch its saddle-curved pores.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 1.0, "MAX": 4.5 }, { "NAME": "uThickness", "TYPE": "float", "DEFAULT": 0.12, "MIN": 0.04, "MAX": 0.32 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 0.65 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float bass = shapeAudio(audioBass) * uAudioGain;
    
    vec3 ro = vec3(sin(t)*0.5, cos(t)*0.5, TIME * 0.8 * uSpeed);
    vec3 rd = normalize(vec3(uv, 1.0 - 0.2 * length(uv)));
    
    float d = 0.0;
    float th = uThickness + 0.04 * bass;
    for(int i=0; i<56; i++) {
        vec3 p = ro + rd * d;
        vec3 q = p * uScale;
        float gy = abs(dot(sin(q), cos(q.zxy))) - th;
        if(gy < 0.002 || d > 12.0) break;
        d += max(gy * 0.5, 0.015);
    }
    
    vec3 col = vec3(0.0);
    if(d < 12.0) {
        vec3 p = ro + rd * d;
        vec3 q = p * uScale;
        vec3 n = normalize(cos(q) * sin(q.zxy) - sin(q) * cos(q.zxy));
        float fresnel = pow(1.0 - abs(dot(rd, n)), 3.0);
        col = mix(vec3(0.05, 0.6, 0.9), vec3(0.9, 0.2, 0.8), fresnel) * uGlow * (1.0 + 2.0 * bass);
    }
    
    col = col / (1.0 + col);
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = smoothstep(0.02, 0.08, luma);
    gl_FragColor = vec4(col * alpha, alpha);
}
