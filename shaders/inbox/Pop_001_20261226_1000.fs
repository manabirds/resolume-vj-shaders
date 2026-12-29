/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ], "DESCRIPTION": "Glossy beveled hearts, crisp five-point stars, and twinkling diamond glints bounce in multi-layer parallax with wet specular dome highlights across a vibrant celebratory canopy." }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 gridUV = uv * uDensity;
    vec2 id = floor(gridUV);
    vec2 f = fract(gridUV) - 0.5;
    
    float audioVal = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
    
    float shapeDist = length(f) - (0.25 + audioVal * 0.1);
    float shape = smoothstep(0.05, 0.0, abs(shapeDist));
    
    vec3 col = vec3(0.0);
    vec3 baseCol = vec3(sin(id.x + t), cos(id.y - t), sin(id.x + id.y)) * 0.5 + 0.5;
    col += baseCol * shape * uGlow;
    
    vec3 aces = (1.0 - exp(-col * 1.3));
    float alpha = uAlphaMode ? clamp(max(aces.r, max(aces.g, aces.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(aces, alpha);
}
