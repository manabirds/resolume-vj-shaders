/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Multiple wave emitters produce squared-amplitude standing-wave interference quantized crisply onto a glowing diamond-square lattice surrounded by pitch-black interstitial gaps. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 24.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uCellCollapse", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float audioMod = shapeAudio(audioBass) * uAudioGain;

    // Rotate to diamond lattice
    float c = 0.70710678, s = 0.70710678;
    mat2 rot = mat2(c, -s, s, c);
    vec2 p = rot * uv * uScale;

    float wave = 0.0;
    const int SOURCES = 5;
    for(int i = 0; i < SOURCES; i++) {
        float fi = float(i);
        vec2 center = vec2(sin(t + fi * 1.256) * 2.0, cos(t * 0.8 + fi * 2.1) * 2.0);
        float dist = length(p - center);
        wave += sin(dist * 2.0 - t * 3.0) / (dist + 0.5);
    }
    
    float squaredAmp = wave * wave * (0.5 + audioMod);
    
    vec2 q = fract(p) - 0.5;
    float gridDist = max(abs(q.x), abs(q.y));
    float cellMask = smoothstep(0.48 - uCellCollapse * 0.1, 0.5, gridDist);
    
    vec3 cyan = vec3(0.05, 0.85, 0.95);
    vec3 magenta = vec3(0.95, 0.15, 0.85);
    vec3 col = mix(cyan, magenta, squaredAmp) * squaredAmp * uGlow;
    col *= (1.0 - cellMask);

    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
        col *= smoothstep(0.02, 0.08, luma);
    }

    gl_FragColor = vec4(col, alpha);
}
