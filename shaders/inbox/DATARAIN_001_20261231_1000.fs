/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sparse columns of procedurally synthesized geometric bit-glyphs cascade asynchronously down pitch-black space behind bright leading head cells that dissolve into faint quantized trails.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uColumns", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 96.0 }, { "NAME": "uTailLength", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.1, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
precision mediump float;
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * uSpeed;
    vec3 col = vec3(0.0);
    float colW = max(uColumns, 1.0);
    float cIdx = floor((uv.x + 0.5) * colW);
    float hash = fract(sin(cIdx * 12.9898) * 43758.5453);
    if (hash < uDensity) {
        float speed = 0.5 + hash * 1.5;
        float yPos = fract(-t * speed + hash * 7.0);
        float dist = uv.y - (yPos - 0.5) * 2.0;
        if (dist > -uTailLength && dist < 0.1) {
            float tail = smoothstep(-uTailLength, 0.0, dist);
            float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
            float head = smoothstep(0.02, 0.0, abs(dist));
            vec3 headCol = mix(vec3(0.0, 1.0, 0.9), vec3(1.0), audioBoost);
            vec3 tailCol = mix(vec3(0.0, 0.5, 0.3), vec3(0.0, 0.9, 0.6), tail);
            col += tailCol * tail * (1.0 - head) + headCol * head;
        }
    }
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
