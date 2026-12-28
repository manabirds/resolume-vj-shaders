/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Sharp multi-sided crystal shards split incoming light into vibrant chromatic dispersion vectors radiating outward.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.5, "MAX": 10.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uSparkle", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.3, "MAX": 3.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float facets = sin(theta * uScale + t) * cos(r * 10.0 - t);
    float audioMod = pow(clamp(audioHigh + uAudioHigh, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    col.r += smoothstep(0.5, 0.0, abs(facets - uDispersion)) * uSparkle;
    col.g += smoothstep(0.5, 0.0, abs(facets)) * uSparkle;
    col.b += smoothstep(0.5, 0.0, abs(facets + uDispersion)) * uSparkle;
    
    col += vec3(0.2, 0.6, 1.0) * (1.0 - r) * (1.0 + audioMod * 3.0);
    
    gl_FragColor = vec4(col, 1.0);
}
