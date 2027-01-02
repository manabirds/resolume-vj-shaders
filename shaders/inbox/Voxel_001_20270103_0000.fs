/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "An undulating field of 3D isometric cubes rises and falls in coordinated sinusoidal phase arrays, casting hard directional shades across top and side faces.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 20.0 }, { "NAME": "uHeight", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.5, 8.0) * 0.785398;
    float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 p = uv * uScale;
    p.y += t;
    
    vec2 id = floor(p);
    vec2 f = fract(p) - 0.5;
    
    float wave = sin(id.x * 0.5 + t) * cos(id.y * 0.5 - t) * (uHeight + bass * 1.5);
    float cubeDist = max(abs(f.x), abs(f.y));
    
    vec3 col = vec3(0.0);
    if (cubeDist < 0.42) {
        float shade = 0.5 + 0.5 * wave;
        vec3 baseColor = vec3(0.05, 0.8, 0.9) * shade + vec3(0.9, 0.1, 0.5) * (1.0 - shade);
        if (cubeDist > 0.38) {
            baseColor = vec3(0.9, 0.9, 1.0) * uGlow;
        }
        col = baseColor;
    }
    
    col = col / (1.0 + col);
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
