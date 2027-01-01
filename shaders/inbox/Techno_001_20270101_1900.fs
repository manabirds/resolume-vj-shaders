/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Heavy industrial steel monoliths rotate under dynamic point lighting with brushed metal highlights and sharp glowing edges.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

float sdBox(vec2 p, vec2 b) {
    vec2 d = abs(p) - b;
    return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5);
    
    float c = cos(t), s = sin(t);
    mat2 rot = mat2(c, -s, s, c);
    vec2 p = rot * uv;
    
    float d1 = sdBox(p, vec2(0.4, 0.4));
    float d2 = sdBox(p + vec2(sin(t*2.0)*0.2, 0.0), vec2(0.15, 0.6));
    float scene = abs(d1) - 0.02;
    scene = min(scene, abs(d2) - 0.01);
    
    vec2 grid = fract(p * 8.0) - 0.5;
    float panel = min(abs(grid.x), abs(grid.y));
    
    vec3 col = vec3(0.0);
    float edge = smoothstep(0.03, 0.0, scene);
    float inner = smoothstep(0.01, 0.0, scene + 0.05);
    
    vec3 metal = mix(vec3(0.15, 0.18, 0.22), vec3(0.35, 0.4, 0.45), panel);
    metal += vec3(1.0, 0.2, 0.1) * (1.0 - smoothstep(0.0, 0.1, abs(scene))) * (0.8 + bass * 1.5);
    
    col = metal * edge + vec3(0.0, 0.8, 1.0) * (1.0 - inner) * uGlow;
    col = acesApprox(col);
    
    gl_FragColor = vec4(col, 1.0);
}
