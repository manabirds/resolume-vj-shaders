/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial plasma ball with electric arcs LED overlay.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uArcCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 }, { "NAME": "uTurbulence", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.3, "MAX": 1.2 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float noise(vec2 p) {
    return fract(sin(dot(p, vec2(43.12, 17.33))) * 43758.5453);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.4, 8.0) * 0.785398;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float audioP = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    float arcSum = 0.0;
    for (int i = 0; i < 10; i++) {
        if (float(i) >= uArcCount) continue;
        float fi = float(i);
        float angleOffset = fi * 1.28 + tCircle.x * (1.0 + fi * 0.2);
        float turb = noise(vec2(theta * 3.0 + fi, tCircle.y * uTurbulence)) * 0.5;
        float d = abs(mod(theta - angleOffset + 3.14159, 6.28318) - 3.14159);
        float arc = smoothstep(0.1 + audioP * 0.1, 0.0, d + abs(r - uRadius * 0.5 - turb * 0.2));
        arcSum += arc / (d + 0.05);
    }
    
    vec3 col = vec3(0.0);
    vec3 cyan = vec3(0.0, 0.9, 1.0);
    vec3 violet = vec3(0.6, 0.1, 1.0);
    
    col += cyan * arcSum * 0.15;
    col += violet * arcSum * 0.1;
    col += vec3(1.0) * smoothstep(uRadius, 0.0, r) * 0.3;
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
