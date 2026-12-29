/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "High-saturation neon fluid ribbons twist inward into a furious ultraviolet whirlpool, generating vivid color contrasts and rapid organic shape transitions.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed * 0.05, 1.0);
    float t = loopProgress * 6.2831853;
    float bassBoost = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
    
    float r = length(uv) * uScale;
    float theta = atan(uv.y, uv.x);
    
    float spiral = theta + 3.0 * log(r + 0.1) - t + bassBoost;
    float plasma = sin(spiral * 3.0) * cos(r * 5.0 - t);
    
    vec3 neonPink = vec3(1.0, 0.1, 0.6);
    vec3 electricBlue = vec3(0.0, 0.8, 1.0);
    vec3 deepPurple = vec3(0.3, 0.0, 0.5);
    
    vec3 col = mix(deepPurple, neonPink, abs(plasma));
    col += electricBlue * pow(abs(plasma), 2.0) * uGlow;
    
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
