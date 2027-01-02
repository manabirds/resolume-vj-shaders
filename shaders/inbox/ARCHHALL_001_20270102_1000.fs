/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer4 / Main Visual] Symmetrical rounded neon light arches rush endlessly overhead down a futuristic dark corridor, casting shimmering distorted reflections across a glossy wet mirror floor.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uArchSpacing", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uFogDensity", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    vec3 col = vec3(0.0);
    float lowVal = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    if (uv.y < 0.0) {
        uv.y = -uv.y + 0.05 * sin(uv.x * 20.0 + t);
    }
    
    float z = uScale / (abs(uv.y) + 0.05) + t * 2.0;
    float slice = mod(z, uArchSpacing);
    float archDist = abs(abs(uv.x) - 0.6) - 0.1;
    
    float archGlow = 0.05 / (abs(archDist) + 0.01) * smoothstep(0.0, 0.5, slice);
    vec3 archCol = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.1, 0.8), sin(z * 0.5) * 0.5 + 0.5);
    
    col += archCol * archGlow * (1.0 + lowVal * 1.5) * exp(-uFogDensity * slice);
    
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
