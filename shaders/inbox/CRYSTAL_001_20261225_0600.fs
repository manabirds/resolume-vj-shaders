/*{ "ISFVSN": "2.0", "DESCRIPTION": "Immersive crystal facet refraction and prismatic diamond sparkles for Layer 4.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.5, "MAX": 10.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 }, { "NAME": "uSparkle", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.3, "MAX": 3.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
precision mediump float;
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 st = uv * uScale;
    
    mat2 rot = mat2(cos(t), -sin(t), sin(t), cos(t));
    st = rot * st;
    
    vec2 gv = fract(st) - 0.5;
    vec2 id = floor(st);
    float n = fract(sin(dot(id, vec2(12.9898, 78.233))) * 43758.5453);
    
    float d = length(gv);
    float facet = sin(gv.x * 6.0 + n * 6.28) * cos(gv.y * 6.0 - t);
    
    float audioBoost = shapeAudio(uAudioHigh);
    float sparkleGlint = pow(clamp(facet * 0.5 + 0.5, 0.0, 1.0), 4.0) * uSparkle * (1.0 + audioBoost * 2.0);
    
    vec3 col = vec3(0.05, 0.15, 0.3) + vec3(0.0, 0.8, 1.0) * sparkleGlint;
    col += vec3(0.9, 0.2, 0.8) * abs(facet) * 0.5;
    col += vec3(1.0, 1.0, 1.0) * smoothstep(0.4, 0.45, abs(gv.x)) * sparkleGlint;
    
    gl_FragColor = vec4(col, 1.0);
}
