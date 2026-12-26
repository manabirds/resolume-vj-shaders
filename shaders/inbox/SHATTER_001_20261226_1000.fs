/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial Voronoi impact-glass fracture veins glow strictly along crisp cell borders with pure pitch-black transparent shards for Layer 3.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.5, "MIN": 3.0, "MAX": 16.0 }, { "NAME": "uCrackWidth", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.01, "MAX": 0.09 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 } ]}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    vec2 warpUV = vec2(theta * 1.5, r * uScale + sin(t) * shapeAudio(audioBass) * uAudioGain);
    vec2 n = floor(warpUV), f = fract(warpUV);
    float d1 = 8.0, d2 = 8.0;
    for(int j = -1; j <= 1; j++) {
        for(int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = 0.5 + 0.5 * sin(t + 6.28 * fract(sin(vec2(dot(n + g, vec2(127.1, 311.7)), dot(n + g, vec2(269.5, 183.3)))) * 43758.5453));
            vec2 r_cell = g + o - f;
            float d = dot(r_cell, r_cell);
            if(d < d1) {
                d2 = d1; d1 = d;
            } else if(d < d2) {
                d2 = d;
            }
        }
    }
    float edge = sqrt(d2) - sqrt(d1);
    float crack = smoothstep(uCrackWidth, 0.0, edge);
    vec3 col = vec3(0.22, 0.74, 0.97) * crack * (1.0 + shapeAudio(audioMed) * 2.0);
    col += vec3(1.0) * smoothstep(uCrackWidth * 0.3, 0.0, edge);
    col = acesApprox(col * uGlow);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
