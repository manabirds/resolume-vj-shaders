/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A tall vertical column of tilted LED halo rings pivots on unseen gimbals over pure black space as segmented arc pulses race along opposing rotational tracks.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "uTiltAmp", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uSegCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 32.0 }, { "NAME": "uChaseSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
precision mediump float;
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = TIME * uSpeed;
    vec3 col = vec3(0.0);
    const int NUM_RINGS = 7;
    float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    for (int i = 0; i < NUM_RINGS; i++) {
        float fi = float(i) - 3.0;
        float yCenter = fi * 0.18 + sin(t * 0.5 + fi) * 0.05;
        float tilt = uTiltAmp * cos(t * 0.3 + fi);
        vec2 p = uv - vec2(0.0, yCenter);
        p.y /= (0.3 + 0.1 * abs(tilt));
        float r = length(p);
        float ringRadius = 0.5 + bass * 0.1;
        float ringDist = abs(r - ringRadius);
        float angle = atan(p.y, p.x);
        float segId = floor((angle + 3.14159265) / (6.2831853 / uSegCount));
        float segHash = fract(sin(segId + fi * 17.5) * 43758.5453);
        float chase = step(0.5, fract(angle * 0.5 / 3.14159265 + t * uChaseSpeed * 0.2 + segHash));
        float intensity = smoothstep(0.03, 0.0, ringDist) * (0.3 + 0.7 * chase) * uGlow;
        vec3 ringCol = mix(vec3(0.1, 0.7, 1.0), vec3(0.8, 0.9, 1.0), segHash);
        col += ringCol * intensity * (1.0 / (1.0 + abs(fi) * 0.2));
    }
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
