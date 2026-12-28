/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Vast interstellar gas clouds and glowing ionized dust filaments billow across a deep cosmic background of distant stars.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    vec2 p = uv * uScale;
    float n = sin(p.x + t) * cos(p.y - t);
    
    vec3 col = mix(vec3(0.02, 0.01, 0.08), vec3(0.1, 0.4, 0.8), abs(n) * uDensity);
    col += vec3(0.8, 0.2, 0.9) * pow(1.0 - abs(n), 3.0) * (1.0 + uAudioLow);
    
    // Stardust
    float stars = fract(sin(dot(uv, vec2(12.9898, 78.233))) * 43758.5453);
    if (stars > 0.98) {
        col += vec3(1.0) * uStarfield * (stars - 0.98) * 50.0;
    }
    
    gl_FragColor = vec4(col, 1.0);
}
