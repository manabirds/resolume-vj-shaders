/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Buoyant thermal convection plumes rise and diffuse across the full frame, outlined by crisp quantized isotherm boundary contours shifting continuously across an infrared radiometric scale.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uContourBoost", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHeatBias", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.4, "MAX": 0.4 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float hash(vec2 p) { return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453); }
float noise(vec2 p) {
    vec2 i = floor(p), f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i + vec2(0,0)), hash(i + vec2(1,0)), f.x),
               mix(hash(i + vec2(0,1)), hash(i + vec2(1,1)), f.x), f.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 p = uv * uScale;
    p.y -= t * 0.4;
    
    float n1 = noise(p);
    float n2 = noise(p + vec2(n1 * 1.5, t * 0.2));
    float T = clamp(n2 + uHeatBias + audioMod * 0.2, 0.0, 1.0);
    
    vec3 col = vec3(0.0);
    if (T < 0.25) col = mix(vec3(0.0, 0.1, 0.3), vec3(0.2, 0.0, 0.5), T * 4.0);
    else if (T < 0.5) col = mix(vec3(0.2, 0.0, 0.5), vec3(0.8, 0.1, 0.4), (T - 0.25) * 4.0);
    else if (T < 0.75) col = mix(vec3(0.8, 0.1, 0.4), vec3(1.0, 0.6, 0.0), (T - 0.5) * 4.0);
    else col = mix(vec3(1.0, 0.6, 0.0), vec3(1.0, 1.0, 0.8), (T - 0.75) * 4.0);
    
    float isotherm = abs(sin(T * 31.4159));
    col += vec3(1.0) * pow(isotherm, 4.0) * uContourBoost;
    
    gl_FragColor = vec4(col, 1.0);
}
