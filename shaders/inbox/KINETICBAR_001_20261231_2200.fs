/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Twin vertical pillars of high-intensity luminescent rectangular segments rhythmically pulse outward from the horizontal baseline toward the upper ceiling.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 12.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.3, "MAX": 1.4 }, { "NAME": "uStrobe", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = vec2(abs(uv.x), uv.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 12; i++) {
        if (float(i) >= uBarCount) continue;
        float fi = float(i);
        float yPos = -0.7 + fi * 0.13 * uSpread + sin(t + fi * 0.5) * 0.08;
        float xPos = 0.25 + cos(t * 0.5 + fi) * 0.05;
        vec2 barCenter = vec2(xPos, yPos);
        vec2 d = p - barCenter;
        float box = length(max(abs(d) - vec2(0.02, 0.05), 0.0));
        float st = step(0.5, sin(t * 8.0 * uStrobe + fi));
        float intensity = (1.0 - smoothstep(0.0, 0.015, box)) * (0.5 + 0.5 * st) * (1.0 + audioBoost * 2.0);
        vec3 barColor = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.6, 0.1), sin(fi + t) * 0.5 + 0.5);
        col += barColor * intensity * 1.5;
    }
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
