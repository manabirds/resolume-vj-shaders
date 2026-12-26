/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "A tilted forty-five-degree isometric wire mesh floats inside pitch black space as crossing acoustic ripples lift shimmering diamond crests and recessed dark troughs. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 }, { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.02, "MAX": 0.35 }, { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.005, "MAX": 0.06 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float audioMod = shapeAudio(audioMid) * 1.5;

    // 45 degree rotation for isometric diamond grid
    float c = 0.70710678, s = 0.70710678;
    mat2 rot45 = mat2(c, -s, s, c);
    vec2 p = rot45 * uv * uScale;

    vec3 col = vec3(0.0);
    float waveSum = 0.0;
    const int MAX_R = 12;
    for(int i=0; i<MAX_R; i++) {
        float fi = float(i);
        float phaseOff = fi * 0.5235987 + t;
        float w = sin(p.x * 0.5 + phaseOff) * cos(p.y * 0.5 - phaseOff);
        waveSum += w;
    }
    
    float amp = uAmplitude + audioMod * 0.15;
    float height = waveSum * amp;
    
    // Wire grid SDF approximation using fract
    vec2 grid = abs(fract(p - 0.5) - 0.5) / fwidth(p);
    float line = min(grid.x, grid.y);
    float wire = 1.0 - min(line, 1.0);
    
    // Micro crosshair nodes at grid intersections
    vec2 nodeP = abs(fract(p) - 0.5);
    float node = max(nodeP.x, nodeP.y);
    float nodeSdf = step(node, uNodeSize);

    vec3 baseColor = vec3(0.02, 0.71, 0.83); // electric cyan
    vec3 iceColor = vec3(0.65, 0.92, 1.0);
    vec3 whiteCol = vec3(1.0);

    col += baseColor * wire * (0.6 + abs(height) * 2.5);
    col += iceColor * nodeSdf * (1.2 + audioMod);
    col += whiteCol * max(0.0, height) * wire * 0.8;

    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
        col *= smoothstep(0.02, 0.08, luma);
    }

    gl_FragColor = vec4(col, alpha);
}
