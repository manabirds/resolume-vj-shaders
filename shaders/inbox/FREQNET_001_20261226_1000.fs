/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A futuristic audio-reactive frequency network constellation connects glowing analytical nodes with traveling signal pulses across a black void.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uLinkDist", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 0.8 }, { "NAME": "uPulseSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 4.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
const int MAX_NODES = 14;
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec3 col = vec3(0.0);
    vec2 nodes[MAX_NODES];
    float bass = shapeAudio(uAudioLow);
    float mid = shapeAudio(uAudioMid);
    float high = shapeAudio(uAudioHigh);
    for(int i = 0; i < MAX_NODES; i++) {
        float fi = float(i);
        float ang = t * (0.5 + fi * 0.1) + fi * 2.45;
        float rad = 0.35 * uScale * (0.8 + 0.2 * sin(fi * 3.7 + t));
        nodes[i] = vec2(cos(ang), sin(ang)) * rad;
    }
    for(int i = 0; i < MAX_NODES; i++) {
        float dNode = length(uv - nodes[i]);
        col += vec3(0.2, 0.7, 1.0) * smoothstep(0.03, 0.005, dNode) * (1.0 + bass * 2.0);
        col += vec3(0.9, 0.9, 1.0) * smoothstep(0.01, 0.002, dNode);
        for(int j = i + 1; j < MAX_NODES; j++) {
            vec2 a = nodes[i];
            vec2 b = nodes[j];
            float dist = length(a - b);
            if(dist < uLinkDist) {
                vec2 pa = uv - a, ba = b - a;
                float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
                float dSeg = length(pa - ba * h);
                float fw = max(fwidth(dSeg), 1e-4);
                float lineAlpha = smoothstep(0.006 + fw, 0.002, dSeg) * (1.0 - dist / uLinkDist);
                float pulse = fract(t * uPulseSpeed * 0.5 + float(i + j) * 0.3);
                vec2 pPos = mix(a, b, pulse);
                float pDist = length(uv - pPos);
                col += vec3(0.3, 0.8, 1.0) * lineAlpha * (0.5 + mid);
                col += vec3(1.0) * smoothstep(0.02, 0.002, pDist) * (1.0 + high * 3.0);
            }
        }
    }
    float rDist = length(uv);
    float centerMask = smoothstep(uCenterDim - 0.05, uCenterDim + 0.15, rDist);
    col *= centerMask;
    col = acesApprox(col * uGlow);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
