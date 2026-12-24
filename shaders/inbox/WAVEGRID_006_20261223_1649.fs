/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 45-degree isometric acoustic wave mesh with glowing intersection nodes and pure black background.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 }, { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.02, "MAX": 0.35 }, { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.005, "MAX": 0.06 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
mat2 rot45 = mat2(0.7071, -0.7071, 0.7071, 0.7071);

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
    vec2 pos = rot45 * uv * uScale;
    
    float t = mod(TIME * uSpeed * 0.785398, 6.2831853);
    float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) * 0.5;
    
    float wave = sin(pos.x * 0.8 + t) * cos(pos.y * 0.8 - t) * (uAmplitude + audioMod);
    pos.y += wave * 2.0;
    
    vec2 g = fract(pos) - 0.5;
    float d = length(g);
    
    float nodes = smoothstep(uNodeSize + 0.01, uNodeSize, d);
    float gridLines = smoothstep(0.08, 0.03, abs(g.x)) + smoothstep(0.08, 0.03, abs(g.y));
    
    vec3 col = vec3(0.0, 0.8, 1.0) * nodes * 2.0;
    col += vec3(0.1, 0.4, 0.9) * gridLines * 0.4;
    col += vec3(1.0, 1.0, 1.0) * smoothstep(0.005, 0.0, abs(d - uNodeSize)) * 1.5;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
