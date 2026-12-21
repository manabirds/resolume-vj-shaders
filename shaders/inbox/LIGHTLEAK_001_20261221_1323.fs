/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Cinematic Anamorphic Light Leaks, Bokeh Discs and Flare Trails",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uStreakLength", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uWarmth", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#define TWO_PI 6.28318530718

vec2 nodePos(int i, float t) {
    float fi = float(i) * 1.047;
    return vec2(
        sin(t * 0.8 + fi) * 0.55 + cos(t * 0.4 + fi * 2.0) * 0.15,
        cos(t * 0.6 + fi * 1.5) * 0.35 + sin(t * 0.9 + fi) * 0.1
    );
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
    float midBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) + audioMed * 0.4;

    vec3 col = vec3(0.0);
    vec3 coolTone = vec3(0.05, 0.4, 0.9);
    vec3 warmTone = vec3(1.0, 0.5, 0.15);

    for (int i = 0; i < 6; i++) {
        float fi = float(i);
        vec2 p = nodePos(i, loopT);
        vec2 d = uv - p;

        // Anamorphic horizontal streak (stretched X)
        vec2 streakUV = vec2(d.x / (uStreakLength * 2.5), d.y * 3.2);
        float streak = 0.006 / (dot(streakUV, streakUV) + 0.0035);

        // Radial soft bokeh disc
        float r = length(d);
        float bokeh = smoothstep(0.22, 0.03, r) * exp(-r * 3.0);

        // Node color temperature blend
        float nodeWarmth = fract(uWarmth + fi * 0.16);
        vec3 nodeCol = mix(coolTone, warmTone, nodeWarmth);
        if (mod(fi, 2.0) > 0.5) nodeCol = mix(nodeCol, vec3(0.8, 0.1, 0.6), 0.5);

        float power = (streak * 0.8 + bokeh * 0.6) * uGlow * (1.0 + midBoost * 1.5);
        col += nodeCol * power;
    }

    // Tone mapping and vignetting
    col = col / (col + vec3(1.0));
    col *= smoothstep(1.3, 0.3, length(uv));
    gl_FragColor = vec4(col, 1.0);
}
