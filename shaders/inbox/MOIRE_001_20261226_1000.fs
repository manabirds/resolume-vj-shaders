/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 }, { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 }, { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ], "DESCRIPTION": "Offset concentric polar wave rings cross a shearing parallel grating to carve high-contrast razor laser interference fringes across an asymmetric stage void for Layer 3 additive projection." }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 p1 = uv - vec2(uOffset, 0.0) * tCircle;
    vec2 p2 = uv + vec2(uOffset, 0.0) * tCircle;
    
    float r1 = length(p1);
    float r2 = length(p2);
    
    float wave1 = sin(r1 * uDensity - t * 2.0);
    float wave2 = cos(r2 * uDensity + t * 1.5);
    
    float angle = atan(uv.y, uv.x) + t * 0.3;
    float grid = sin((uv.x * cos(angle) - uv.y * sin(angle)) * uDensity * 0.7);
    
    float interference = (wave1 * 0.5 + wave2 * 0.5) * grid;
    float val = abs(interference);
    
    float audioBoost = pow(clamp(uAudioFFT, 0.0, 1.0), 2.5);
    val += audioBoost * 0.4;
    
    float beam = exp(-val * uSharpness);
    
    vec3 col = vec3(0.1, 0.8, 1.0) * beam * 1.5;
    col += vec3(0.9, 0.2, 1.0) * pow(beam, 2.0);
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
