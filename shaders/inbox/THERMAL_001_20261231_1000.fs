/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Buoyant convection plumes swirl across a full-frame infrared heat map, traced by razor-sharp quantized isotherm contour lines separating smoldering cool edges from incandescent cores.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uContourBoost", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHeatBias", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.4, "MAX": 0.4 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453); }
float noise(vec2 p) {
    vec2 i = floor(p), f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), f.x),
               mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x), f.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    float bass = shapeAudio(uAudioLow);
    
    vec2 p = uv * uScale;
    p.y += t * 0.3;
    
    float n1 = noise(p);
    float n2 = noise(p + vec2(n1 * 1.5, t * 0.2));
    float T = clamp(n2 + uHeatBias + bass * 0.2, 0.0, 1.0);
    
    float contour = abs(sin(T * 35.0));
    contour = pow(1.0 - contour, 4.0) * uContourBoost;
    
    vec3 col = vec3(0.0);
    if (T < 0.25) col = mix(vec3(0.0, 0.0, 0.5), vec3(0.0, 0.4, 0.8), T * 4.0);
    else if (T < 0.5) col = mix(vec3(0.0, 0.4, 0.8), vec3(0.6, 0.0, 0.8), (T - 0.25) * 4.0);
    else if (T < 0.75) col = mix(vec3(0.6, 0.0, 0.8), vec3(1.0, 0.3, 0.0), (T - 0.5) * 4.0);
    else col = mix(vec3(1.0, 0.3, 0.0), vec3(1.0, 1.0, 0.8), (T - 0.75) * 4.0);
    
    col += vec3(1.0) * contour;
    col = col / (1.0 + col);
    
    gl_FragColor = vec4(col, 1.0);
}
