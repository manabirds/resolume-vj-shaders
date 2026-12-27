/*{ "ISFVSN": "2.0", "DESCRIPTION": "Vast interstellar gas clouds swirl with glowing ionized filaments and drifting stardust particles, illuminated from within by hidden stellar nurseries.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float noise(vec2 p) {
    return sin(p.x * 12.9898 + p.y * 78.233) * 43758.5453;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    
    uv *= uScale;
    vec2 q = uv + vec2(sin(t * 0.3), cos(t * 0.2));
    
    float n = sin(q.x * 3.0 + t) * cos(q.y * 3.0 - t);
    float audioShaped = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = mix(
        vec3(0.05, 0.0, 0.15),
        vec3(0.2, 0.5, 0.9),
        clamp(n * uDensity + 0.5, 0.0, 1.0)
    );
    
    // Stardust
    float star = step(0.97, fract(sin(dot(uv, vec2(12.9898, 78.233))) * 43758.5453));
    col += vec3(star * uStarfield * (1.0 + audioShaped));
    
    gl_FragColor = vec4(col, 1.0);
}
