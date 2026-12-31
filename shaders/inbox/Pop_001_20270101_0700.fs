/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Plump 2.5D glossy candy hearts and multi-pointed sparkling stars float with crisp specular rim highlights and rich saturated pop-art color gradients.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    uv *= uScale;
    uv.y += sin(t + uv.x * 2.0) * 0.2;
    
    vec2 p = fract(uv) - 0.5;
    float d = length(p);
    float heart = abs(p.x) + p.y;
    float shape = smoothstep(0.35 + audioBoost * 0.1, 0.33, heart);
    
    vec3 col = vec3(1.0, 0.2, 0.6) * shape;
    col += vec3(0.2, 0.9, 1.0) * (1.0 - smoothstep(0.0, 0.2, d)) * shape;
    col += vec3(1.0, 0.9, 0.2) * smoothstep(0.4, 0.45, d);
    
    gl_FragColor = vec4(col * uGlow, 1.0);
}
