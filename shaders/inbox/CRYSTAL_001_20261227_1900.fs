/*{ "ISFVSN": "2.0", "DESCRIPTION": "A sprawling crystalline matrix of razor-sharp triangular facets splits ambient white light into intense rainbow caustic rays and glittering diamond glints.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.5, "MAX": 10.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 }, { "NAME": "uSparkle", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.3, "MAX": 3.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    
    uv *= uScale;
    mat2 rot = mat2(cos(t * 0.2), -sin(t * 0.2), sin(t * 0.2), cos(t * 0.2));
    uv = rot * uv;
    
    vec2 gv = fract(uv) - 0.5;
    vec2 id = floor(uv);
    
    float n = sin(id.x * 12.9898 + id.y * 78.233) * 43758.5453;
    float facetVal = fract(n);
    
    float d = length(gv - vec2(facetVal - 0.5));
    float sparkle = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) * 1.5;
    
    vec3 col = vec3(0.05, 0.1, 0.2);
    vec3 prism = vec3(
        sin(d * 20.0 - t * 4.0 + uDispersion),
        sin(d * 20.0 - t * 4.0),
        sin(d * 20.0 - t * 4.0 - uDispersion)
    ) * 0.5 + 0.5;
    
    float edge = smoothstep(0.05, 0.0, abs(d - 0.2));
    col += prism * edge * uSparkle * (1.0 + sparkle);
    
    gl_FragColor = vec4(col, 1.0);
}
