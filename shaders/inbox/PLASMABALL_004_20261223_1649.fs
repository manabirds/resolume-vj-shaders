/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial Plasma Discharge", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uArcCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 }, { "NAME": "uTurbulence", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.3, "MAX": 1.2 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float hash(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.28318530718;
    float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);

    float r = length(uv);
    float theta = atan(uv.y, uv.x);

    vec3 col = vec3(0.0);
    int count = int(uArcCount + 0.5);

    for (int i = 0; i < 10; i++) {
        if (i >= count) continue;
        float fi = float(i);
        float arcAngle = fi * (6.2831853 / float(count)) + sin(t + fi) * 0.2;
        float angleDiff = abs(mod(theta - arcAngle + 3.14159, 6.2831853) - 3.14159);
        
        float noiseVal = sin(r * 10.0 - t * 3.0 + fi * 2.0) * uTurbulence;
        float arcWidth = 0.02 + audioBoost * 0.01;
        float arc = smoothstep(arcWidth, 0.0, angleDiff * r + abs(noiseVal) * 0.1);
        
        float radialFalloff = smoothstep(uRadius, 0.0, r);
        vec3 arcColor = mix(vec3(0.0, 0.8, 1.0), vec3(0.8, 0.2, 1.0), fi / 10.0);
        col += arcColor * arc * radialFalloff * (1.0 + audioBoost * 2.0);
    }

    float centerGlow = 0.005 / (r * r + 1e-4) * smoothstep(uRadius, 0.0, r);
    col += vec3(1.0) * centerGlow * (1.0 + audioBoost);

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }

    gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
