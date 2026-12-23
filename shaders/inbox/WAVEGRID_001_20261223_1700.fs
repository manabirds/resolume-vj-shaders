/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 45-degree isometric acoustic wave mesh", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 }, { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.02, "MAX": 0.35 }, { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.005, "MAX": 0.06 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);

    mat2 rot45 = mat2(0.7071, -0.7071, 0.7071, 0.7071);
    vec2 p = rot45 * uv * uScale;
    
    float wave = sin(p.x + t) * cos(p.y - t) * (uAmplitude + audioMod * 0.1);
    vec2 grid = fract(p + wave) - 0.5;
    float dist = length(grid);
    
    float lines = smoothstep(0.48, 0.5, max(abs(grid.x), abs(grid.y)));
    float nodes = smoothstep(uNodeSize, 0.0, dist);
    
    vec3 col = vec3(0.0, 0.8, 1.0) * (1.0 - lines) + vec3(1.0, 1.0, 1.0) * nodes;
    col *= (1.5 - length(uv));

    col = col / (col + vec3(1.0));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
