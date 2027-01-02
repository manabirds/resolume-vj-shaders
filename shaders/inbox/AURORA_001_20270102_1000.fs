/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Luminous curtains of northern lights drape high across the entire frame, combining anisotropic vertical ion rays with gently undulating ribbons shifting seamlessly from emerald bases into violet zenith fringes.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uHeight", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.7 }, { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123); }
float noise(vec2 p) {
    vec2 i = floor(p), f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i + vec2(0, 0)), hash(i + vec2(1, 0)), f.x),
               mix(hash(i + vec2(0, 1)), hash(i + vec2(1, 1)), f.x), f.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec2 st = vec2(uv.x * uScale, uv.y * 0.2 + t * 0.2);
    float n = 0.0;
    float amp = 0.5;
    for (int i = 0; i < 3; i++) {
        n += noise(st) * amp;
        st *= 2.0;
        amp *= 0.5;
    }
    
    float curtain = smoothstep(uHeight, uHeight + 0.4, uv.y + n * 0.3);
    curtain *= exp(-abs(uv.y - uHeight) * 3.0);
    
    vec3 col = mix(vec3(0.0, 0.8, 0.4), vec3(0.2, 0.1, 0.8), uv.y + 0.5);
    col += vec3(0.5, 0.0, 0.5) * audioMod;
    col *= curtain * uIntensity;
    
    gl_FragColor = vec4(col, 1.0);
}
