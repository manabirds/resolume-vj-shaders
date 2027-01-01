/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A 45-degree isometric acoustic wave mesh ripples with complex interference nodes across an expansive dark matrix.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 }, { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.02, "MAX": 0.35 }, { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.005, "MAX": 0.06 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float mid = shapeAudio(audioMid + uAudioMid);
    
    mat2 rot45 = mat2(0.707, -0.707, 0.707, 0.707);
    vec2 p = rot45 * uv * uScale;
    
    float wave = sin(p.x + t) * cos(p.y - t) * uAmplitude * (1.0 + mid);
    vec2 grid = abs(fract(p + wave) - 0.5) / fwidth(p);
    float line = min(grid.x, grid.y);
    
    float mesh = smoothstep(uNodeSize, 0.0, line);
    vec3 col = vec3(0.0, 0.8, 1.0) * mesh;
    
    col = col / (1.0 + col);
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? smoothstep(0.02, 0.08, lum) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}
